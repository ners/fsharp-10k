namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3932 =
    | Foo of Foo3931
    | Bar

[<RequireQualifiedAccess>]
module Foo3932 =
    let foo: Foo3932 = Foo3932.Foo Foo3931.foo

    let tryGetFoo (foo: Foo3932) : Foo3931 option =
        match foo with
        | Foo3932.Foo foo -> Some foo
        | Foo3932.Bar -> None
