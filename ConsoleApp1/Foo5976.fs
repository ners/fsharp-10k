namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5976 =
    | Foo of Foo5975
    | Bar

[<RequireQualifiedAccess>]
module Foo5976 =
    let foo: Foo5976 = Foo5976.Foo Foo5975.foo

    let tryGetFoo (foo: Foo5976) : Foo5975 option =
        match foo with
        | Foo5976.Foo foo -> Some foo
        | Foo5976.Bar -> None
