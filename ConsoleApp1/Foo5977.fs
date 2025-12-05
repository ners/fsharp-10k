namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5977 =
    | Foo of Foo5976
    | Bar

[<RequireQualifiedAccess>]
module Foo5977 =
    let foo: Foo5977 = Foo5977.Foo Foo5976.foo

    let tryGetFoo (foo: Foo5977) : Foo5976 option =
        match foo with
        | Foo5977.Foo foo -> Some foo
        | Foo5977.Bar -> None
