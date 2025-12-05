namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo914 =
    | Foo of Foo913
    | Bar

[<RequireQualifiedAccess>]
module Foo914 =
    let foo: Foo914 = Foo914.Foo Foo913.foo

    let tryGetFoo (foo: Foo914) : Foo913 option =
        match foo with
        | Foo914.Foo foo -> Some foo
        | Foo914.Bar -> None
