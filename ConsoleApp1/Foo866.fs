namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo866 = Foo of Foo865 | Bar

[<RequireQualifiedAccess>]
module Foo866 =
    let foo: Foo866 = Foo866.Foo Foo865.foo
