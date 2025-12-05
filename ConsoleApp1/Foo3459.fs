namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3459 =
    | Foo of Foo3458
    | Bar

[<RequireQualifiedAccess>]
module Foo3459 =
    let foo: Foo3459 = Foo3459.Foo Foo3458.foo

    let tryGetFoo (foo: Foo3459) : Foo3458 option =
        match foo with
        | Foo3459.Foo foo -> Some foo
        | Foo3459.Bar -> None
