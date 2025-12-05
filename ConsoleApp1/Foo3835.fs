namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3835 =
    | Foo of Foo3834
    | Bar

[<RequireQualifiedAccess>]
module Foo3835 =
    let foo: Foo3835 = Foo3835.Foo Foo3834.foo

    let tryGetFoo (foo: Foo3835) : Foo3834 option =
        match foo with
        | Foo3835.Foo foo -> Some foo
        | Foo3835.Bar -> None
