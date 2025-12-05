namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5872 =
    | Foo of Foo5871
    | Bar

[<RequireQualifiedAccess>]
module Foo5872 =
    let foo: Foo5872 = Foo5872.Foo Foo5871.foo

    let tryGetFoo (foo: Foo5872) : Foo5871 option =
        match foo with
        | Foo5872.Foo foo -> Some foo
        | Foo5872.Bar -> None
