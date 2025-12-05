namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo81 =
    | Foo of Foo80
    | Bar

[<RequireQualifiedAccess>]
module Foo81 =
    let foo: Foo81 = Foo81.Foo Foo80.foo

    let tryGetFoo (foo: Foo81) : Foo80 option =
        match foo with
        | Foo81.Foo foo -> Some foo
        | Foo81.Bar -> None
