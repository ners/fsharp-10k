namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8791 =
    | Foo of Foo8790
    | Bar

[<RequireQualifiedAccess>]
module Foo8791 =
    let foo: Foo8791 = Foo8791.Foo Foo8790.foo

    let tryGetFoo (foo: Foo8791) : Foo8790 option =
        match foo with
        | Foo8791.Foo foo -> Some foo
        | Foo8791.Bar -> None
