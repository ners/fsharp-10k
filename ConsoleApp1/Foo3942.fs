namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3942 =
    | Foo of Foo3941
    | Bar

[<RequireQualifiedAccess>]
module Foo3942 =
    let foo: Foo3942 = Foo3942.Foo Foo3941.foo

    let tryGetFoo (foo: Foo3942) : Foo3941 option =
        match foo with
        | Foo3942.Foo foo -> Some foo
        | Foo3942.Bar -> None
