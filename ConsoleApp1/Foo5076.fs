namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5076 =
    | Foo of Foo5075
    | Bar

[<RequireQualifiedAccess>]
module Foo5076 =
    let foo: Foo5076 = Foo5076.Foo Foo5075.foo

    let tryGetFoo (foo: Foo5076) : Foo5075 option =
        match foo with
        | Foo5076.Foo foo -> Some foo
        | Foo5076.Bar -> None
