namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5853 =
    | Foo of Foo5852
    | Bar

[<RequireQualifiedAccess>]
module Foo5853 =
    let foo: Foo5853 = Foo5853.Foo Foo5852.foo

    let tryGetFoo (foo: Foo5853) : Foo5852 option =
        match foo with
        | Foo5853.Foo foo -> Some foo
        | Foo5853.Bar -> None
