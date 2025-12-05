namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8552 =
    | Foo of Foo8551
    | Bar

[<RequireQualifiedAccess>]
module Foo8552 =
    let foo: Foo8552 = Foo8552.Foo Foo8551.foo

    let tryGetFoo (foo: Foo8552) : Foo8551 option =
        match foo with
        | Foo8552.Foo foo -> Some foo
        | Foo8552.Bar -> None
