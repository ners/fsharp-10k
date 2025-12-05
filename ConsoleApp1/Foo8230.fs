namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8230 =
    | Foo of Foo8229
    | Bar

[<RequireQualifiedAccess>]
module Foo8230 =
    let foo: Foo8230 = Foo8230.Foo Foo8229.foo

    let tryGetFoo (foo: Foo8230) : Foo8229 option =
        match foo with
        | Foo8230.Foo foo -> Some foo
        | Foo8230.Bar -> None
