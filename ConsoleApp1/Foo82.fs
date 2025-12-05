namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo82 =
    | Foo of Foo81
    | Bar

[<RequireQualifiedAccess>]
module Foo82 =
    let foo: Foo82 = Foo82.Foo Foo81.foo

    let tryGetFoo (foo: Foo82) : Foo81 option =
        match foo with
        | Foo82.Foo foo -> Some foo
        | Foo82.Bar -> None
