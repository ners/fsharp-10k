namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5929 =
    | Foo of Foo5928
    | Bar

[<RequireQualifiedAccess>]
module Foo5929 =
    let foo: Foo5929 = Foo5929.Foo Foo5928.foo

    let tryGetFoo (foo: Foo5929) : Foo5928 option =
        match foo with
        | Foo5929.Foo foo -> Some foo
        | Foo5929.Bar -> None
