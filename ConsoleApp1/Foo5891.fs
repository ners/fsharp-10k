namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5891 =
    | Foo of Foo5890
    | Bar

[<RequireQualifiedAccess>]
module Foo5891 =
    let foo: Foo5891 = Foo5891.Foo Foo5890.foo

    let tryGetFoo (foo: Foo5891) : Foo5890 option =
        match foo with
        | Foo5891.Foo foo -> Some foo
        | Foo5891.Bar -> None
