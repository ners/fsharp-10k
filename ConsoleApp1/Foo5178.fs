namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5178 =
    | Foo of Foo5177
    | Bar

[<RequireQualifiedAccess>]
module Foo5178 =
    let foo: Foo5178 = Foo5178.Foo Foo5177.foo

    let tryGetFoo (foo: Foo5178) : Foo5177 option =
        match foo with
        | Foo5178.Foo foo -> Some foo
        | Foo5178.Bar -> None
