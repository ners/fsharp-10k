namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8697 =
    | Foo of Foo8696
    | Bar

[<RequireQualifiedAccess>]
module Foo8697 =
    let foo: Foo8697 = Foo8697.Foo Foo8696.foo

    let tryGetFoo (foo: Foo8697) : Foo8696 option =
        match foo with
        | Foo8697.Foo foo -> Some foo
        | Foo8697.Bar -> None
