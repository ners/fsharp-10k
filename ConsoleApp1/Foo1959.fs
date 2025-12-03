namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1959 = Foo of Foo1958 | Bar

[<RequireQualifiedAccess>]
module Foo1959 =
    let foo: Foo1959 = Foo1959.Foo Foo1958.foo
