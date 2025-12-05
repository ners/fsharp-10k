namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8358 =
    | Foo of Foo8357
    | Bar

[<RequireQualifiedAccess>]
module Foo8358 =
    let foo: Foo8358 = Foo8358.Foo Foo8357.foo

    let tryGetFoo (foo: Foo8358) : Foo8357 option =
        match foo with
        | Foo8358.Foo foo -> Some foo
        | Foo8358.Bar -> None
