namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5729 =
    | Foo of Foo5728
    | Bar

[<RequireQualifiedAccess>]
module Foo5729 =
    let foo: Foo5729 = Foo5729.Foo Foo5728.foo

    let tryGetFoo (foo: Foo5729) : Foo5728 option =
        match foo with
        | Foo5729.Foo foo -> Some foo
        | Foo5729.Bar -> None
