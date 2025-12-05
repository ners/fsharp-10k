namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo544 =
    | Foo of Foo543
    | Bar

[<RequireQualifiedAccess>]
module Foo544 =
    let foo: Foo544 = Foo544.Foo Foo543.foo

    let tryGetFoo (foo: Foo544) : Foo543 option =
        match foo with
        | Foo544.Foo foo -> Some foo
        | Foo544.Bar -> None
