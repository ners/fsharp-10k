namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3834 =
    | Foo of Foo3833
    | Bar

[<RequireQualifiedAccess>]
module Foo3834 =
    let foo: Foo3834 = Foo3834.Foo Foo3833.foo

    let tryGetFoo (foo: Foo3834) : Foo3833 option =
        match foo with
        | Foo3834.Foo foo -> Some foo
        | Foo3834.Bar -> None
