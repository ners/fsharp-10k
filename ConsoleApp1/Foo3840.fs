namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3840 =
    | Foo of Foo3839
    | Bar

[<RequireQualifiedAccess>]
module Foo3840 =
    let foo: Foo3840 = Foo3840.Foo Foo3839.foo

    let tryGetFoo (foo: Foo3840) : Foo3839 option =
        match foo with
        | Foo3840.Foo foo -> Some foo
        | Foo3840.Bar -> None
