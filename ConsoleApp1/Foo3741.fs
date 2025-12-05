namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3741 =
    | Foo of Foo3740
    | Bar

[<RequireQualifiedAccess>]
module Foo3741 =
    let foo: Foo3741 = Foo3741.Foo Foo3740.foo

    let tryGetFoo (foo: Foo3741) : Foo3740 option =
        match foo with
        | Foo3741.Foo foo -> Some foo
        | Foo3741.Bar -> None
