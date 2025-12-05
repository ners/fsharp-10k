namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8350 =
    | Foo of Foo8349
    | Bar

[<RequireQualifiedAccess>]
module Foo8350 =
    let foo: Foo8350 = Foo8350.Foo Foo8349.foo

    let tryGetFoo (foo: Foo8350) : Foo8349 option =
        match foo with
        | Foo8350.Foo foo -> Some foo
        | Foo8350.Bar -> None
