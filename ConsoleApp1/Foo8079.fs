namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8079 =
    | Foo of Foo8078
    | Bar

[<RequireQualifiedAccess>]
module Foo8079 =
    let foo: Foo8079 = Foo8079.Foo Foo8078.foo

    let tryGetFoo (foo: Foo8079) : Foo8078 option =
        match foo with
        | Foo8079.Foo foo -> Some foo
        | Foo8079.Bar -> None
