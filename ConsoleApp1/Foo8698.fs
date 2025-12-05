namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8698 =
    | Foo of Foo8697
    | Bar

[<RequireQualifiedAccess>]
module Foo8698 =
    let foo: Foo8698 = Foo8698.Foo Foo8697.foo

    let tryGetFoo (foo: Foo8698) : Foo8697 option =
        match foo with
        | Foo8698.Foo foo -> Some foo
        | Foo8698.Bar -> None
