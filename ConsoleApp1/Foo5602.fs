namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5602 =
    | Foo of Foo5601
    | Bar

[<RequireQualifiedAccess>]
module Foo5602 =
    let foo: Foo5602 = Foo5602.Foo Foo5601.foo

    let tryGetFoo (foo: Foo5602) : Foo5601 option =
        match foo with
        | Foo5602.Foo foo -> Some foo
        | Foo5602.Bar -> None
