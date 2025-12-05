namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4937 =
    | Foo of Foo4936
    | Bar

[<RequireQualifiedAccess>]
module Foo4937 =
    let foo: Foo4937 = Foo4937.Foo Foo4936.foo

    let tryGetFoo (foo: Foo4937) : Foo4936 option =
        match foo with
        | Foo4937.Foo foo -> Some foo
        | Foo4937.Bar -> None
