namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7947 = Foo of Foo7946 | Bar

[<RequireQualifiedAccess>]
module Foo7947 =
    let foo: Foo7947 = Foo7947.Foo Foo7946.foo
