namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8987 =
    | Foo of Foo8986
    | Bar

[<RequireQualifiedAccess>]
module Foo8987 =
    let foo: Foo8987 = Foo8987.Foo Foo8986.foo

    let tryGetFoo (foo: Foo8987) : Foo8986 option =
        match foo with
        | Foo8987.Foo foo -> Some foo
        | Foo8987.Bar -> None
