namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3943 =
    | Foo of Foo3942
    | Bar

[<RequireQualifiedAccess>]
module Foo3943 =
    let foo: Foo3943 = Foo3943.Foo Foo3942.foo

    let tryGetFoo (foo: Foo3943) : Foo3942 option =
        match foo with
        | Foo3943.Foo foo -> Some foo
        | Foo3943.Bar -> None
