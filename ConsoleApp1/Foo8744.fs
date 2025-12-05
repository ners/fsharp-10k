namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8744 =
    | Foo of Foo8743
    | Bar

[<RequireQualifiedAccess>]
module Foo8744 =
    let foo: Foo8744 = Foo8744.Foo Foo8743.foo

    let tryGetFoo (foo: Foo8744) : Foo8743 option =
        match foo with
        | Foo8744.Foo foo -> Some foo
        | Foo8744.Bar -> None
