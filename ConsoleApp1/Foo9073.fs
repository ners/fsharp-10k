namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9073 = Foo of Foo9072 | Bar

[<RequireQualifiedAccess>]
module Foo9073 =
    let foo: Foo9073 = Foo9073.Foo Foo9072.foo
