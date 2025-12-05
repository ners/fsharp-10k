namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8680 =
    | Foo of Foo8679
    | Bar

[<RequireQualifiedAccess>]
module Foo8680 =
    let foo: Foo8680 = Foo8680.Foo Foo8679.foo

    let tryGetFoo (foo: Foo8680) : Foo8679 option =
        match foo with
        | Foo8680.Foo foo -> Some foo
        | Foo8680.Bar -> None
