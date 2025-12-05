namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8280 =
    | Foo of Foo8279
    | Bar

[<RequireQualifiedAccess>]
module Foo8280 =
    let foo: Foo8280 = Foo8280.Foo Foo8279.foo

    let tryGetFoo (foo: Foo8280) : Foo8279 option =
        match foo with
        | Foo8280.Foo foo -> Some foo
        | Foo8280.Bar -> None
