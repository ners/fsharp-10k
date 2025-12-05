namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8301 =
    | Foo of Foo8300
    | Bar

[<RequireQualifiedAccess>]
module Foo8301 =
    let foo: Foo8301 = Foo8301.Foo Foo8300.foo

    let tryGetFoo (foo: Foo8301) : Foo8300 option =
        match foo with
        | Foo8301.Foo foo -> Some foo
        | Foo8301.Bar -> None
