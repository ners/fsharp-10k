namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4867 = Foo of Foo4866 | Bar

[<RequireQualifiedAccess>]
module Foo4867 =
    let foo: Foo4867 = Foo4867.Foo Foo4866.foo
