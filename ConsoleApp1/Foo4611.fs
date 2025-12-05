namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4611 =
    | Foo of Foo4610
    | Bar

[<RequireQualifiedAccess>]
module Foo4611 =
    let foo: Foo4611 = Foo4611.Foo Foo4610.foo

    let tryGetFoo (foo: Foo4611) : Foo4610 option =
        match foo with
        | Foo4611.Foo foo -> Some foo
        | Foo4611.Bar -> None
