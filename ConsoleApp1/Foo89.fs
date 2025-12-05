namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo89 =
    | Foo of Foo88
    | Bar

[<RequireQualifiedAccess>]
module Foo89 =
    let foo: Foo89 = Foo89.Foo Foo88.foo

    let tryGetFoo (foo: Foo89) : Foo88 option =
        match foo with
        | Foo89.Foo foo -> Some foo
        | Foo89.Bar -> None
