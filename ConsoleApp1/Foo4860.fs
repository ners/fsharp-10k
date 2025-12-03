namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4860 = Foo of Foo4859 | Bar

[<RequireQualifiedAccess>]
module Foo4860 =
    let foo: Foo4860 = Foo4860.Foo Foo4859.foo
