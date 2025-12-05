namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5937 =
    | Foo of Foo5936
    | Bar

[<RequireQualifiedAccess>]
module Foo5937 =
    let foo: Foo5937 = Foo5937.Foo Foo5936.foo

    let tryGetFoo (foo: Foo5937) : Foo5936 option =
        match foo with
        | Foo5937.Foo foo -> Some foo
        | Foo5937.Bar -> None
