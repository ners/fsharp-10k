namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3092 =
    | Foo of Foo3091
    | Bar

[<RequireQualifiedAccess>]
module Foo3092 =
    let foo: Foo3092 = Foo3092.Foo Foo3091.foo

    let tryGetFoo (foo: Foo3092) : Foo3091 option =
        match foo with
        | Foo3092.Foo foo -> Some foo
        | Foo3092.Bar -> None
