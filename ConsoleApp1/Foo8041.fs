namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8041 =
    | Foo of Foo8040
    | Bar

[<RequireQualifiedAccess>]
module Foo8041 =
    let foo: Foo8041 = Foo8041.Foo Foo8040.foo

    let tryGetFoo (foo: Foo8041) : Foo8040 option =
        match foo with
        | Foo8041.Foo foo -> Some foo
        | Foo8041.Bar -> None
