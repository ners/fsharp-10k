namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5927 =
    | Foo of Foo5926
    | Bar

[<RequireQualifiedAccess>]
module Foo5927 =
    let foo: Foo5927 = Foo5927.Foo Foo5926.foo

    let tryGetFoo (foo: Foo5927) : Foo5926 option =
        match foo with
        | Foo5927.Foo foo -> Some foo
        | Foo5927.Bar -> None
