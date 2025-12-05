namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3707 =
    | Foo of Foo3706
    | Bar

[<RequireQualifiedAccess>]
module Foo3707 =
    let foo: Foo3707 = Foo3707.Foo Foo3706.foo

    let tryGetFoo (foo: Foo3707) : Foo3706 option =
        match foo with
        | Foo3707.Foo foo -> Some foo
        | Foo3707.Bar -> None
