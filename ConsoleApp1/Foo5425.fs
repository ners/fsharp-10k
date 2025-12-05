namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5425 =
    | Foo of Foo5424
    | Bar

[<RequireQualifiedAccess>]
module Foo5425 =
    let foo: Foo5425 = Foo5425.Foo Foo5424.foo

    let tryGetFoo (foo: Foo5425) : Foo5424 option =
        match foo with
        | Foo5425.Foo foo -> Some foo
        | Foo5425.Bar -> None
