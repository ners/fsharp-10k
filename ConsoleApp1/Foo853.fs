namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo853 =
    | Foo of Foo852
    | Bar

[<RequireQualifiedAccess>]
module Foo853 =
    let foo: Foo853 = Foo853.Foo Foo852.foo

    let tryGetFoo (foo: Foo853) : Foo852 option =
        match foo with
        | Foo853.Foo foo -> Some foo
        | Foo853.Bar -> None
