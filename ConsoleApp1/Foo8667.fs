namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8667 =
    | Foo of Foo8666
    | Bar

[<RequireQualifiedAccess>]
module Foo8667 =
    let foo: Foo8667 = Foo8667.Foo Foo8666.foo

    let tryGetFoo (foo: Foo8667) : Foo8666 option =
        match foo with
        | Foo8667.Foo foo -> Some foo
        | Foo8667.Bar -> None
