namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo609 =
    | Foo of Foo608
    | Bar

[<RequireQualifiedAccess>]
module Foo609 =
    let foo: Foo609 = Foo609.Foo Foo608.foo

    let tryGetFoo (foo: Foo609) : Foo608 option =
        match foo with
        | Foo609.Foo foo -> Some foo
        | Foo609.Bar -> None
