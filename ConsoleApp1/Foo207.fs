namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo207 = Foo of Foo206 | Bar

[<RequireQualifiedAccess>]
module Foo207 =
    let foo: Foo207 = Foo207.Foo Foo206.foo
