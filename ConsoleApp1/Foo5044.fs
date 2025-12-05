namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5044 =
    | Foo of Foo5043
    | Bar

[<RequireQualifiedAccess>]
module Foo5044 =
    let foo: Foo5044 = Foo5044.Foo Foo5043.foo

    let tryGetFoo (foo: Foo5044) : Foo5043 option =
        match foo with
        | Foo5044.Foo foo -> Some foo
        | Foo5044.Bar -> None
