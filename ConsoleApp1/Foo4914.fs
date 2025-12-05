namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4914 =
    | Foo of Foo4913
    | Bar

[<RequireQualifiedAccess>]
module Foo4914 =
    let foo: Foo4914 = Foo4914.Foo Foo4913.foo

    let tryGetFoo (foo: Foo4914) : Foo4913 option =
        match foo with
        | Foo4914.Foo foo -> Some foo
        | Foo4914.Bar -> None
