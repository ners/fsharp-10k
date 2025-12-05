namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8679 =
    | Foo of Foo8678
    | Bar

[<RequireQualifiedAccess>]
module Foo8679 =
    let foo: Foo8679 = Foo8679.Foo Foo8678.foo

    let tryGetFoo (foo: Foo8679) : Foo8678 option =
        match foo with
        | Foo8679.Foo foo -> Some foo
        | Foo8679.Bar -> None
