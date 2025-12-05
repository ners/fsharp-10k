namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8914 =
    | Foo of Foo8913
    | Bar

[<RequireQualifiedAccess>]
module Foo8914 =
    let foo: Foo8914 = Foo8914.Foo Foo8913.foo

    let tryGetFoo (foo: Foo8914) : Foo8913 option =
        match foo with
        | Foo8914.Foo foo -> Some foo
        | Foo8914.Bar -> None
