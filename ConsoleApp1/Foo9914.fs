namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9914 =
    | Foo of Foo9913
    | Bar

[<RequireQualifiedAccess>]
module Foo9914 =
    let foo: Foo9914 = Foo9914.Foo Foo9913.foo

    let tryGetFoo (foo: Foo9914) : Foo9913 option =
        match foo with
        | Foo9914.Foo foo -> Some foo
        | Foo9914.Bar -> None
