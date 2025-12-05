namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8910 =
    | Foo of Foo8909
    | Bar

[<RequireQualifiedAccess>]
module Foo8910 =
    let foo: Foo8910 = Foo8910.Foo Foo8909.foo

    let tryGetFoo (foo: Foo8910) : Foo8909 option =
        match foo with
        | Foo8910.Foo foo -> Some foo
        | Foo8910.Bar -> None
