namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8114 =
    | Foo of Foo8113
    | Bar

[<RequireQualifiedAccess>]
module Foo8114 =
    let foo: Foo8114 = Foo8114.Foo Foo8113.foo

    let tryGetFoo (foo: Foo8114) : Foo8113 option =
        match foo with
        | Foo8114.Foo foo -> Some foo
        | Foo8114.Bar -> None
