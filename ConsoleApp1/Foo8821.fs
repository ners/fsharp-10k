namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8821 =
    | Foo of Foo8820
    | Bar

[<RequireQualifiedAccess>]
module Foo8821 =
    let foo: Foo8821 = Foo8821.Foo Foo8820.foo

    let tryGetFoo (foo: Foo8821) : Foo8820 option =
        match foo with
        | Foo8821.Foo foo -> Some foo
        | Foo8821.Bar -> None
