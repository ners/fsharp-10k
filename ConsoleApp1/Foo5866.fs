namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5866 = Foo of Foo5865 | Bar

[<RequireQualifiedAccess>]
module Foo5866 =
    let foo: Foo5866 = Foo5866.Foo Foo5865.foo
